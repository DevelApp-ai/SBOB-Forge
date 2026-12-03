package core

import (
	"testing"

	"go.uber.org/mock/gomock"
)

func TestVerifiesWithMockedClient(t *testing.T) {
	ctrl := gomock.NewController(t)
	defer ctrl.Finish()
	var client ReleaseClient
	Verify(client)
}
